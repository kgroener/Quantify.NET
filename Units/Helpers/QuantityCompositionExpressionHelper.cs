using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Helpers
{
    internal class QuantityCompositionPart
    {
        public QuantityCompositionPart(IQuantityMetadata metadata)
        {
            Metadata = metadata;
            Power = 1;
        }

        public IQuantityMetadata Metadata { get; }
        public int Power { get; set; }
    }

    internal static class QuantityCompositionExpressionHelper
    {
        public static QuantityCompositionPart[] ProcessCompositionExpression(Expression<Func<QuantityContainer, double>> expression)
        {
            if (expression is LambdaExpression lambdaExpression)
            {
                var body = lambdaExpression.Body;

                return GetQuantityMetadatas(body);
            }

            throw new ArgumentException();
        }



        private static QuantityCompositionPart[] GetQuantityMetadatas(Expression expression)
        {
            switch (expression)
            {
                case BinaryExpression binaryExpression:
                    {
                        var leftBody = binaryExpression.Left;
                        var rightBody = binaryExpression.Right;

                        if (IsPowerNotation(binaryExpression))
                        {
                            var quantityPart = GetQuantityPowerCompositionPart(rightBody, leftBody);
                            return new[] { quantityPart };
                        }

                        var leftQuantities = GetQuantityMetadatas(leftBody);
                        var rightQuantities = GetQuantityMetadatas(rightBody);

                        if (binaryExpression.NodeType == ExpressionType.Divide)
                        {
                            foreach (var rightQuantity in rightQuantities)
                            {
                                rightQuantity.Power *= -1;
                            }
                        }

                        return leftQuantities.Concat(rightQuantities).ToArray();
                    }
                case UnaryExpression unaryExpression:
                    {
                        return GetQuantityMetadatas(unaryExpression.Operand);
                    }
                case MemberExpression memberExpression:
                {
                    var quantityMetadata = GetQuantityMetadataFromMemberExpression(memberExpression);

                    return new[] {new QuantityCompositionPart(quantityMetadata)};
                }
            }
            
            return Array.Empty<QuantityCompositionPart>();
        }

        private static bool IsPowerNotation(BinaryExpression binaryExpression)
        {
            return binaryExpression.NodeType == ExpressionType.ExclusiveOr || binaryExpression.NodeType == ExpressionType.Power;
        }

        private static QuantityCompositionPart GetQuantityPowerCompositionPart(Expression rightBody, Expression leftBody)
        {
            if (!(rightBody is ConstantExpression constantExpression))
            {
                throw new InvalidOperationException("Only powers to a constant integer are allowed");
            }

            if (!(leftBody is MemberExpression memberExpression))
            {
                throw new InvalidOperationException("Only powers on a Quantity are allowed");
            }

            var metadata = GetQuantityMetadataFromMemberExpression(memberExpression);
            int power = (int) constantExpression.Value;

            var quantityPart = new QuantityCompositionPart(metadata) {Power = power};
            return quantityPart;
        }

        private static IQuantityMetadata GetQuantityMetadataFromMemberExpression(MemberExpression memberExpression)
        {
            if (!(memberExpression.Member is PropertyInfo propertyInfo))
            {
                throw new InvalidOperationException($"Expected a property.");
            }

            if (!typeof(IQuantity).IsAssignableFrom(propertyInfo.PropertyType))
            {
                throw new InvalidOperationException($"Expected a property of type {nameof(IQuantity)}.");
            }

            var metadataProperty = propertyInfo.PropertyType.GetProperty("Metadata", BindingFlags.Static | BindingFlags.NonPublic);
            if (metadataProperty == null)
            {
                throw new InvalidOperationException($"No Metadata property found on type {propertyInfo.PropertyType}");
            }

            return (IQuantityMetadata)metadataProperty.GetValue(null);

        }
    }
}

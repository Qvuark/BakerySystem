using Bakery.Core.Enums;

namespace Bakery.Core.Exceptions;

public class InvalidStatusTransitionException(OrderStatus from, OrderStatus to)
    : DomainException($"Invalid status transition from {from} to {to}") { }

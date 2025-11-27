using System.Linq.Expressions;

namespace Renting.Api.Validation;

/// <summary>
/// Base class for fluent validators.
/// </summary>
/// <typeparam name="T">Type of the model being validated.</typeparam>
public abstract class AbstractValidator<T> : IValidator<T>
{
    private readonly List<IValidationRule<T>> _rules = new();

    /// <summary>
    /// Defines a rule for a specific property using an expression.
    /// </summary>
    /// <typeparam name="TProperty">Type of the property.</typeparam>
    /// <param name="expression">Expression selecting the property.</param>
    /// <returns>Rule builder instance.</returns>
    protected IRuleBuilderInitial<T, TProperty> RuleFor<TProperty>(Expression<Func<T, TProperty>> expression)
    {
        if (expression is null) throw new ArgumentNullException(nameof(expression));

        var propertyName = GetPropertyName(expression);
        var func = expression.Compile();

        var rule = new RuleBuilder<T, TProperty>(func, propertyName);
        _rules.Add(rule);
        return rule;
    }

    /// <inheritdoc />
    public async Task<ValidationResult> ValidateAsync(T instance, CancellationToken cancellationToken = default)
    {
        if (instance is null) throw new ArgumentNullException(nameof(instance));

        var result = new ValidationResult();

        foreach (var rule in _rules)
        {
            var failures = await rule.ValidateAsync(instance, cancellationToken).ConfigureAwait(false);
            foreach (var failure in failures)
            {
                result.Errors.Add(failure);
            }
        }

        return result;
    }

    private static string GetPropertyName<TProperty>(Expression<Func<T, TProperty>> expression)
    {
        if (expression.Body is MemberExpression member)
        {
            return member.Member.Name;
        }

        if (expression.Body is UnaryExpression unary && unary.Operand is MemberExpression memberExpression)
        {
            return memberExpression.Member.Name;
        }

        return typeof(TProperty).Name;
    }

    /// <summary>
    /// Represents a validation rule for a given model type.
    /// </summary>
    /// <typeparam name="TModel">Model type.</typeparam>
    private interface IValidationRule<in TModel>
    {
        Task<IEnumerable<ValidationFailure>> ValidateAsync(TModel instance, CancellationToken cancellationToken);
    }

    /// <summary>
    /// Represents the first step of a rule builder.
    /// </summary>
    /// <typeparam name="TModel">Model type.</typeparam>
    /// <typeparam name="TProperty">Property type.</typeparam>
    public interface IRuleBuilderInitial<out TModel, TProperty>
    {
        IRuleBuilderOptions<TModel, TProperty> NotEmpty();

        IRuleBuilderOptions<TModel, TProperty> Must(Func<TProperty, bool> predicate);
    }

    /// <summary>
    /// Represents configuration options for a validation rule.
    /// </summary>
    /// <typeparam name="TModel">Model type.</typeparam>
    /// <typeparam name="TProperty">Property type.</typeparam>
    public interface IRuleBuilderOptions<out TModel, TProperty> : IRuleBuilderInitial<TModel, TProperty>
    {
        IRuleBuilderOptions<TModel, TProperty> WithMessage(string message);
    }

    /// <summary>
    /// Default implementation of a fluent rule builder.
    /// </summary>
    /// <typeparam name="TModel">Model type.</typeparam>
    /// <typeparam name="TProperty">Property type.</typeparam>
    private sealed class RuleBuilder<TModel, TProperty> : IRuleBuilderOptions<TModel, TProperty>, IValidationRule<TModel>
    {
        private readonly Func<TModel, TProperty> _propertyFunc;
        private readonly string _propertyName;
        private readonly IList<PredicateDefinition> _predicates = new List<PredicateDefinition>();

        public RuleBuilder(Func<TModel, TProperty> propertyFunc, string propertyName)
        {
            _propertyFunc = propertyFunc;
            _propertyName = propertyName;
        }

        public IRuleBuilderOptions<TModel, TProperty> NotEmpty()
        {
            bool Predicate(TProperty value)
            {
                if (value is null) return false;
                if (value is string s) return !string.IsNullOrWhiteSpace(s);
                if (value is Guid g) return g != Guid.Empty;
                if (value is DateTime dt) return dt != default;
                return true;
            }

            _predicates.Add(new PredicateDefinition(Predicate, "The value must not be empty."));
            return this;
        }

        public IRuleBuilderOptions<TModel, TProperty> Must(Func<TProperty, bool> predicate)
        {
            if (predicate is null) throw new ArgumentNullException(nameof(predicate));

            _predicates.Add(new PredicateDefinition(predicate, "The specified condition was not satisfied."));
            return this;
        }

        public IRuleBuilderOptions<TModel, TProperty> WithMessage(string message)
        {
            if (_predicates.Count == 0)
            {
                throw new InvalidOperationException("WithMessage must be called after a predicate has been configured.");
            }

            _predicates[_predicates.Count - 1] = _predicates[_predicates.Count - 1] with { Message = message };
            return this;
        }

        public Task<IEnumerable<ValidationFailure>> ValidateAsync(TModel instance, CancellationToken cancellationToken)
        {
            var value = _propertyFunc(instance);

            var failures = _predicates
                .Where(p => !p.Predicate(value))
                .Select(p => new ValidationFailure
                {
                    PropertyName = _propertyName,
                    ErrorMessage = p.Message
                })
                .ToArray();

            return Task.FromResult<IEnumerable<ValidationFailure>>(failures);
        }

        private readonly record struct PredicateDefinition(Func<TProperty, bool> Predicate, string Message);
    }
}

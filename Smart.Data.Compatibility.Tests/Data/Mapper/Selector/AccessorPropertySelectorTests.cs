namespace Smart.Data.Mapper.Selector;

using Smart.Data.Accessor.Attributes;

public sealed class AccessorPropertySelectorTests
{
    [Theory]
    [InlineData("UserId", nameof(Entity.UserId))]
    [InlineData("USERID", nameof(Entity.UserId))]
    [InlineData("user_id", nameof(Entity.UserId))]
    [InlineData("user_name", nameof(Entity.USERNAME))]
    [InlineData("CODE_VALUE", nameof(Entity.Code))]
    [InlineData("code_value", nameof(Entity.Code))]
    [InlineData("Order", nameof(Entity.OrderValue))]
    [InlineData("Code", null)]
    [InlineData("Secret", null)]
    [InlineData("Unknown", null)]
    public void SelectProperty(string name, string? expected)
    {
        Assert.Equal(expected, Select<Entity>(name));
    }

    [Theory]
    [InlineData("user_id", nameof(PriorityEntity.Exact))]
    [InlineData("User_Id", nameof(PriorityEntity.CaseInsensitive))]
    [InlineData("user__id", nameof(PriorityEntity.Pascal))]
    public void SelectPropertyByPriority(string name, string expected)
    {
        Assert.Equal(expected, Select<PriorityEntity>(name));
    }

    private static string? Select<T>(string name) =>
        AccessorPropertySelector.Instance.SelectProperty(typeof(T).GetProperties(), name)?.Name;

    private sealed class Entity
    {
        public int UserId { get; set; }

        public string? USERNAME { get; set; }

        [Name("CODE_VALUE")]
        public string? Code { get; set; }

        [Ignore]
        public int Order { get; set; }

        [Name("Order")]
        public int OrderValue { get; set; }

        [Ignore]
        public string? Secret { get; set; }
    }

    private sealed class PriorityEntity
    {
        [Name("USERID")]
        public int PascalCaseInsensitive { get; set; }

        [Name("UserId")]
        public int Pascal { get; set; }

        [Name("USER_ID")]
        public int CaseInsensitive { get; set; }

        [Name("user_id")]
        public int Exact { get; set; }
    }
}

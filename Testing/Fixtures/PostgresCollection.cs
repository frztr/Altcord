using Testing.Fixtures;

namespace ApplicationTests;

[CollectionDefinition("PostgresCollection")]
public sealed class PostgresCollection : ICollectionFixture<PostgresFixture>
{
}
using InfrastructureTests.Fixtures;

namespace InfrastructureTests;

[CollectionDefinition("Minio collection")]
public sealed class MinioCollection : ICollectionFixture<MinioFixture>;
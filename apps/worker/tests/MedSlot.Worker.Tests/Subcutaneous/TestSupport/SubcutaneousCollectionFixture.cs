namespace MedSlot.Worker.Tests.Subcutaneous.TestSupport;

[CollectionDefinition(nameof(SubcutaneousCollectionFixture))]
public sealed class SubcutaneousCollectionFixture : ICollectionFixture<AzuriteFixture>;

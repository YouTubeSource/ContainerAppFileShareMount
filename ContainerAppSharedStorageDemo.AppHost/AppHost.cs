var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ContainerAppSharedStorageDemo_ReaderApi>("containerappsharedstoragedemo-readerapi");

builder.AddProject<Projects.ContainerAppSharedStorageDemo_WriterApi>("containerappsharedstoragedemo-writerapi");

builder.Build().Run();

### How to push docker images to ACR

##### Use the commands from the root folder

##### Login to ACR
1. docker login sharedstoragedemo.azurecr.io
2. Username
3. Password

##### Building docker images locally and tag them
1. `docker build -f ContainerAppSharedStorageDemo.ReaderApi/Dockerfile -t readerapi:latest .`
2. `docker tag readerapi:latest sharedstoragedemo.azurecr.io/readerapi:latest`
3. `docker push sharedstoragedemo.azurecr.io/readerapi:latest`

##### Push directly to ACR from local machine
`dotnet publish ContainerAppSharedStorageDemo.WriterApi -t:PublishContainer -p:ContainerRegistry=sharedstoragedemo.azurecr.io -p:ContainerRepository=writerapi`
# REST API implementation with C# .NET

This page includes the REST API implementation with C# ASP.NET. I've used version .NET version 10.0.115 for this implementation.

We can use following commands to create the project.

```sh
dotnet new sln -o sample-asp-web-api
cd sample-asp-web-api
dotnet new webapi --use-controllers -o SampleASPWebAPI
dotnet sln add ./SampleASPWebAPI/SampleASPWebAPI.csproj
dotnet new xunit -o SampleASPWebAPI.Tests
dotnet add ./SampleASPWebAPI.Tests/SampleASPWebAPI.Tests.csproj reference ./SampleASPWebAPI/SampleASPWebAPI.csproj
dotnet sln add ./SampleASPWebAPI.Tests/SampleASPWebAPI.Tests.csproj
```


## Steps to run server locally

Before you start the server, please start the MySQL server.


To run the web APIs -

```sh
cd SampleASPWebAPI
dotnet run
```

## Sample cURLs

### Add city

```sh
curl --request POST \
  --url http://localhost:5230/city \
  --header 'Content-Type: application/json' \
  --data '{
	"latitude": "19.076090",
	"longitude": "72.877426",
	"cityName": "Mumbai"
}'
```

### Update city

```sh
curl --request PUT \
  --url http://localhost:5230/city/mumbai \
  --header 'Content-Type: application/json' \
  --data '{
	"latitude": "19.076099",
	"longitude": "72.877426"
}'
```

### Get city info

```sh
curl --request GET --url http://localhost:5230/city/mumbai
```

### Delete city

```sh
curl --request DELETE --url http://localhost:5230/city/mumbai
```

## Unit tests

This project also includes the unit tests for the implementation.

To run all the unit test - 

```sh
cd SampleASPWebAPI.Tests
dotnet test
```

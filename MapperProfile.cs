using System;
using AutoMapper;
using CsvBulkInsertApi;
using CsvBulkInsertApi.Models;

public class MapperProfile: Profile
{
	public MapperProfile()
	{
		CreateMap<PersonFromCsv, Person>();
	}
}

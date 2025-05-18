IF NOT EXISTS (SELECT *
           FROM INFORMATION_SCHEMA.COLUMNS
           WHERE TABLE_NAME = 'CognizantLanguage_ResourcesDB') 
begin
	create database CognizantLanguage_ResourcesDB;
end
go
use CognizantLanguage_ResourcesDB;

create table [dbo].[Resources](
	[Id] uniqueidentifier not null,
	[Name] nvarchar(50) not null,
	constraint PK_Resources primary key (Id),
);

create table [dbo].[Posts](
	[Id] uniqueidentifier not null,
	[SourceUrl] nvarchar(100),
	[ResourceId] uniqueidentifier,
	[Content] nvarchar(max),
	constraint PK_Posts primary key (Id),
	constraint FK_Posts_Resources foreign key (ResourceId) references Resources(Id) on delete set null,
);

create table [dbo].[PhrasePostMatches](
	[Id] uniqueidentifier not null,
	[PhraseId] uniqueidentifier not null,
	[PostId] uniqueidentifier not null,
	constraint PK_PhrasePostMatches primary key (Id),
	constraint FK_PhrasePostMatches_Posts foreign key (PostId) references Posts(Id) on delete cascade,
);

create fulltext catalog FullTextIndexCatalog as default;

create fulltext index on dbo.Posts(Content)  
	key index PK_Posts  
	on FullTextIndexCatalog  
	with change_tracking auto;
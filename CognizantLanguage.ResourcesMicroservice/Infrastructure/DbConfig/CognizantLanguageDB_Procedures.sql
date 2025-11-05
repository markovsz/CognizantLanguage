use CognizantLanguage_ResourcesDB;


/*-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=Posts=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-*/

go
create procedure CreatePost
	@Id uniqueidentifier,
	@SourceUrl nvarchar(100),
	@ResourceId uniqueidentifier,
	@Content nvarchar(max),
	@UserId uniqueidentifier
as
begin
	insert into dbo.Posts
	values (@Id, @SourceUrl, @ResourceId, @Content, @UserId);
end;
go


go
create procedure GetPostById
	@Id uniqueidentifier
as
begin
	select 
		p.Id as Id, 
		p.Content as Content, 
		rs.Id as ResourceId, 
		rs.Name as ResourceName,
		p.SourceUrl as SourceUrl,
		p.UserId as UserId
	from dbo.Posts as p
	join dbo.Resources as rs 
		on rs.Id = p.ResourceId
	where p.Id = @Id;
end;
go


go
create procedure GetPosts
	@Content nvarchar(500),
	@ResourceName nvarchar(50),
	@PhraseId uniqueidentifier,
	@UserId uniqueidentifier,
	@Page int,
	@Size int
as
begin
	if @Content is null or @Content = ''
		select 
			p.Id as Id, 
			p.Content as Content, 
			rs.Id as ResourceId, 
			rs.Name as ResourceName,
			p.SourceUrl as SourceUrl,
			p.UserId as UserId
		from dbo.Posts as p
		join dbo.Resources as rs 
			on rs.Id = p.ResourceId
		left join dbo.PhrasePostMatches as ppm 
			on ppm.PostId = p.Id
		where
			(@ResourceName is null or rs.Name = @ResourceName) and
			(@PhraseId is null or ppm.PhraseId = @PhraseId) and
			(p.UserId = @UserId)
		order by Id
			offset (@Page - 1) rows fetch next @Size rows only;
	else
		select 
			p.Id as Id, 
			p.Content as Content, 
			rs.Id as ResourceId, 
			rs.Name as ResourceName,
			p.SourceUrl as SourceUrl,
			p.UserId as UserId
		from dbo.Posts as p
		join dbo.Resources as rs 
			on rs.Id = p.ResourceId
		left join dbo.PhrasePostMatches as ppm 
			on ppm.PostId = p.Id 
		where
			(contains(p.Content, @Content) or @Content is null) and
			(@ResourceName is null or rs.Name = @ResourceName) and
			(@PhraseId is null or ppm.PhraseId = @PhraseId) and
			(p.UserId = @UserId)
		order by Id
			offset (@Page - 1) rows fetch next @Size rows only;

end;
go


go
create procedure GetPostsCount
	@Content nvarchar(500),
	@ResourceName nvarchar(50),
	@PhraseId uniqueidentifier,
	@UserId uniqueidentifier,
	@Count int output
as
begin
	if @Content is null or @Content = ''
		select @Count = count(*)
		from dbo.Posts as p
		join dbo.Resources as rs 
			on rs.Id = p.ResourceId
		left join dbo.PhrasePostMatches as ppm 
			on ppm.PostId = p.Id
		where
			(@ResourceName is null or rs.Name = @ResourceName) and
			(@PhraseId is null or ppm.PhraseId = @PhraseId) and
			(p.UserId = @UserId);
	else
		select @Count = count(*)
		from dbo.Posts as p
		join dbo.Resources as rs 
			on rs.Id = p.ResourceId
		left join dbo.PhrasePostMatches as ppm 
			on ppm.PostId = p.Id 
		where
			(contains(p.Content, @Content) or @Content is null) and
			(@ResourceName is null or rs.Name = @ResourceName) and
			(@PhraseId is null or ppm.PhraseId = @PhraseId) and
			(p.UserId = @UserId);
end;
go


go
create procedure UpdatePost
	@Id uniqueidentifier,
	@SourceUrl nvarchar(100),
	@ResourceId uniqueidentifier,
	@Content nvarchar(max)
as
begin
	update dbo.Posts
	set SourceUrl = @SourceUrl, 
		ResourceId = @ResourceId, 
		Content = @Content
	where Id = @Id;
end;
go


go
create procedure DeletePostById
	@Id uniqueidentifier
as
begin
	delete dbo.Posts
	where Id = @Id;
end;
go



/*-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=Resources=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-*/

go
create procedure CreateResource
	@Id uniqueidentifier,
	@Name nvarchar(50)
as
begin
	insert into dbo.Resources
	values (@Id, @Name);
end;
go


go
create procedure GetResourceById
	@Id uniqueidentifier
as
begin
	select *
	from dbo.Resources
	where Id = @Id;
end;
go


go
create procedure GetResourceByName
	@Name nvarchar(50)
as
begin
	select *
	from dbo.Resources
	where Name = @Name;
end;
go


go
create procedure GetResources
as
begin
	select *
	from dbo.Resources;
end;
go


go
create procedure UpdateResource
	@Id uniqueidentifier,
	@Name nvarchar(50)
as
begin
	update dbo.Resources
	set Name = @Name
	where Id = @Id;
end;
go


go
create procedure DeleteResourceById
	@Id uniqueidentifier
as
begin
	delete dbo.Resources
	where Id = @Id;
end;
go



/*-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=PhrasePostMatches=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-*/

go
create procedure CreatePhrasePostMatch
	@Id uniqueidentifier,
	@PhraseId uniqueidentifier,
	@PostId uniqueidentifier
as
begin
	insert into dbo.PhrasePostMatches
	values (@Id, @PhraseId, @PostId);
end;
go


go
create procedure GetPhrasePostMatchById
	@Id uniqueidentifier
as
begin
	select *
	from dbo.PhrasePostMatches
	where Id = @Id;
end;
go


go
create procedure GetPhrasePostMatches
	@PostId uniqueidentifier,
	@PhraseId uniqueidentifier,
	@PhraseText nvarchar(100),
	@Page int,
	@Size int
as
begin
	select ppm.Id, ppm.PostId, ppm.PhraseId
	from dbo.PhrasePostMatches as ppm
	join dbo.Posts as p 
		on ppm.PostId = p.Id
	where (@PostId is not null and PostId = @PostId) or
		(@PhraseId is not null and PhraseId = @PhraseId) or
		(@PhraseText is not null and p.Content like @PhraseText)
	order by ppm.Id
		offset ((@Page - 1)*@Size) rows
		fetch next @Size rows only;
end;
go


go
create procedure DeletePhrasePostMatchById
	@Id uniqueidentifier
as
begin
	delete dbo.PhrasePostMatches
	where Id = @Id;
end;
go
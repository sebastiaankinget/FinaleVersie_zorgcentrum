CREATE TABLE [dbo].[TypeAfspraak] (
    [TypeId] INT NOT NULL PRIMARY KEY,
	[Type] VARCHAR(50) NULL,

	[DuurMin] INT NULL
 );

 Insert into [dbo].[TypeAfspraak] ([TypeId], [Type], [DuurMin]) values (1, 'CONSULTATIE', 10);
 Insert into [dbo].[TypeAfspraak] ([TypeId], [Type], [DuurMin]) values (2, 'OPERATIE', 30);
 Insert into [dbo].[TypeAfspraak] ([TypeId], [Type], [DuurMin]) values (3, 'CONTROLE', null);
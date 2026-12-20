CREATE TABLE [dbo].[TypeAfspraak] (
    [Type] VARCHAR(50) NOT NULL  PRIMARY KEY,

	[DuurMin] INT NULL
 );

 Insert into [dbo].[TypeAfspraak] ([Type], [DuurMin]) values ('CONSULTATIE', 10);
 Insert into [dbo].[TypeAfspraak] ([Type], [DuurMin]) values ('OPERATIE', 30);
 Insert into [dbo].[TypeAfspraak] ([Type], [DuurMin]) values ('CONTROLE', null);
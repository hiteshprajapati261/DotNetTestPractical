CREATE TABLE [dbo].[WorkTasks] (
    [Id]          INT            IDENTITY (1, 1) NOT NULL,
    [Title]       NVARCHAR (100)    NOT NULL,
    [Description] NVARCHAR (2000)   NOT NULL,
    [DueDate]     DATETIME          NOT NULL,
    [IsCompleted] BIT               NOT NULL,
    CONSTRAINT [PK_WorkTasks] PRIMARY KEY CLUSTERED ([Id] ASC)
);


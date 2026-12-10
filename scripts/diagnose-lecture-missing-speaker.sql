-- Read-only production diagnostics. No data repair is performed.
-- Check that the reported application number resolves to the logged request.
DECLARE @ApplicationNumber nvarchar(50) = N'ML2026-70212';
DECLARE @LoggedRequestNumber nvarchar(100) = N'LECT-77ac43def273411ca85a4ef132549d8b';

SELECT inbox.ApplicationNumber, inbox.RequestNumber, lecture.Id AS LectureId,
       lecture.SpeakerId, speaker.Id AS ExternalSpeakerId
FROM [Services].[ApplicationInboxRequest] AS inbox
LEFT JOIN [Meetings].[Lecture_New] AS lecture ON lecture.RequestNumber = inbox.RequestNumber
LEFT JOIN [Service].[ExternalSpeaker] AS speaker ON speaker.RequestNumber = lecture.RequestNumber
WHERE inbox.ApplicationNumber = @ApplicationNumber
   OR inbox.RequestNumber = @LoggedRequestNumber;

-- Other lectures that would fail at the same dereference before the fix.
SELECT lecture.Id AS LectureId, lecture.RequestNumber, inbox.ApplicationNumber
FROM [Meetings].[Lecture_New] AS lecture
LEFT JOIN [Services].[ApplicationInboxRequest] AS inbox ON inbox.RequestNumber = lecture.RequestNumber
WHERE lecture.SpeakerId IS NULL
  AND NOT EXISTS (
      SELECT 1 FROM [Service].[ExternalSpeaker] AS speaker
      WHERE speaker.RequestNumber = lecture.RequestNumber
  );

-- Candidates for investigation only. ExternalSpeaker is shared by other services;
-- absence from Lecture_New does not establish that a record is orphaned.
-- Never relink speakers based on timestamps or names alone.
SELECT speaker.Id AS ExternalSpeakerId, speaker.RequestNumber,
       speaker.CreationDate, speaker.CreationUserId
FROM [Service].[ExternalSpeaker] AS speaker
WHERE speaker.RequestNumber LIKE N'LECT-%'
  AND NOT EXISTS (
      SELECT 1 FROM [Meetings].[Lecture_New] AS lecture
      WHERE lecture.RequestNumber = speaker.RequestNumber
  );

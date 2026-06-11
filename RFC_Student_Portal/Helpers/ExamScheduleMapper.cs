using RFC_Student_Portal.ViewModels;
using System.Globalization;

namespace RFC_Student_Portal.Helpers
{
    public static class ExamScheduleMapper
    {
        public static object ToJsonRow(ExamScheduleViewModel schedule)
        {
            return new
            {
                subjectCode = schedule.SubjectCode,
                subjectName = schedule.SubjectName,
                examDate = schedule.ExamDate.ToString("dd-MMM-yyyy", CultureInfo.InvariantCulture),startTime = schedule.StartTime.ToString(@"hh\:mm",CultureInfo.InvariantCulture),
                endTime = schedule.EndTime.ToString(@"hh\:mm",CultureInfo.InvariantCulture),
                roomNo = schedule.RoomNo,
                examType = schedule.ExamType
            };
        }
    }
}
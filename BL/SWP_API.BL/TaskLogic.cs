using SWP_API.DAL;
using SWP_API.Models;
using SWP_API.Shared.Handlers;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SWP_API.BL
{
    public class TaskLogic : LogicBase<TaskDto,TASK>
    {
        public TASK CreateTask(TaskRequest taskRequest)
        {
            try
            {
                using (var lookuplogic = new LookupLogic())
                using (var userlogic = new UserLogic())
                using (var data = new SWPEntities())
                {
                    TASK task = new TASK();

                    int? lookupID = lookuplogic.GetAllByDealerIdAndCategory(0, "Tasks", false).Where(x => x.CODE == "DEMO").FirstOrDefault().ID;
                    var user = userlogic.GetByUserIDandDealerID("fduplessis", taskRequest.dealerId);

                    task.CONTACT_NO = taskRequest.Contact_No;
                    task.CREATED_BY = "fduplessis";
                    task.DATE_CREATED = task.ID != 0 ? task.DATE_CREATED : DateTime.Now;

                    //TODO: Fix later
                    task.DATE_END = taskRequest.startdate;
                    task.DATE_START = taskRequest.startdate;
                    task.DATE_UPDATED = DateTime.Now;
                    task.DEALER_ID = taskRequest.dealerId;
                    //task.DEAL_NUMBER = ;  what goes here?
                    task.DELETED_YN = "N";
                    task.FOR_SALESMAN = "fduplessis";
                    task.TASK_FOR = "H"; 
                    task.IdContact = taskRequest.idContact;
                    task.IdUser = user.Id;
                    task.SYSTEM_GEN_YN = "Y";
                    task.DEAL_NUMBER = 0;
                    task.SHOW_IN_DIARY_YN = "Y";
                    task.LOOKUP_ID = lookupID == null ? 0 : (int)lookupID;                  // task.NOTES = tbNotes.Text;
                    task.OPEN_YN = "N";
                    //task.ORIGINAL_ID = ;
                    //task.ORIGIN_ID = ddlTaskOrigin.SelectedIndex != 0 && int.TryParse(ddlTaskOrigin.SelectedValue, out parseId) ? parseId : (int?)null;
                    //task.OUTLOOK_ID = ;
                    //task.PABX_CDR_ID = ;
                    //task.Recurrence = ;
                    //task.REMINDER_DATE = tbReminder.SelectedDate;
                    //task.REMINDER_DISMISSED = ;
                    //task.SHOW_IN_DIARY_YN = ;
                    task.Snoozed = "N";
                    //task.Snoozed_Until = tbFollowUp.SelectedDate;
                    task.SYSTEM_GEN_YN = "N";
                    //task.TASK_FOLLOWUPS_ID = ;
                    task.TASK_FOR = "I";
                    task.UPDATED_BY = "fduplessis";
                    //task.USER_NOTES = tbUserNotes.Text;

                    data.TASKS.Add(task);
                    data.SaveChanges();

                    return task;
                }
            }
            catch (DbEntityValidationException dbx)
            {
                var ErrorMessage = dbx.EntityValidationErrors
                                   .SelectMany(x => x.ValidationErrors)
                                   .Select(x => x.ErrorMessage);

                var fullErrorMessage = string.Join(";", ErrorMessage);

                var exceptionMessage = string.Concat(dbx.Message, " The validation errors are: ", fullErrorMessage);

                throw new Exception(exceptionMessage);
            }
            catch (Exception ex)
            {
                ErrorHandler.LogException(ex);
                return null;
            }


        }
    }
}

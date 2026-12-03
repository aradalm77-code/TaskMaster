using System;
using System.Web.UI;
using TaskMaster.Domain.Exceptions;
using TaskMaster.WebForm.Components;
using TaskMaster.WebForm.Helpers;

namespace TaskMaster.WebForm.Delegate
{
    public abstract class BasePage : Page
    {
        protected abstract MessageControl MessageControl { get; }
        protected void ExecuteSafely(Action action)
        {
            try
            {
                action();
            }
            catch (AppException ex)
            {
                MessageControl?.ShowMessage(
                    ex.Message,
                    MessageControl.MessageType.Error
                );
            }
            catch (Exception ex)
            {
                MessageControl?.ShowMessage(
                    "An unexpected error occurred.\nPlease try again later.",
                    MessageControl.MessageType.Error
                );
                ExceptionLogger.LogException(ex);
            }
        }
    }
}
using System;
using System.Web.UI;
using TaskMaster.Domain.Exceptions;
using TaskMaster.WebForm.Components;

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
        }
    }
}
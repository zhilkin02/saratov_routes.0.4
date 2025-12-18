using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SaratovRoutes.Views
{
    public class AdminTabbedPageFlyoutMenuItem
    {
        public AdminTabbedPageFlyoutMenuItem()
        {
            TargetType = typeof(AdminTabbedPageFlyoutMenuItem);
        }
        public int Id { get; set; }
        public string Title { get; set; }

        public Type TargetType { get; set; }
    }
}
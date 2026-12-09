// <copyright>
// Copyright 2026 by Kingdom First Solutions
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
// </copyright>
//
using System;
using System.ComponentModel;

using Rock;
using Rock.Data;
using Rock.Web.UI;
using rocks.kfs.StepsToCare;
using rocks.kfs.StepsToCare.Model;

namespace RockWeb.Plugins.rocks_kfs.StepsToCare
{
    #region Block Attributes

    [DisplayName( "Care Need Access Check" )]
    [Category( "KFS > Steps To Care" )]
    [Description( "Checks that the current person may view the care need in the CareNeedId page parameter, and hides the other blocks on the page (such as the History Log) when they may not." )]

    #endregion Block Attributes

    public partial class CareNeedAccessCheck : RockBlock
    {
        #region Keys

        /// <summary>
        /// Keys for the page parameters.
        /// </summary>
        private static class PageParameterKey
        {
            public const string CareNeedId = "CareNeedId";
        }

        #endregion Keys

        #region Base Control Methods

        /*
            12/9/26 - CLAUDE

            The Care Need History page shows the core History Log block with the care need from the CareNeedId page
            parameter as its context entity. Rock only checks VIEW on the context entity (and so CareNeed.IsAuthorized)
            from 17.11 on, so on earlier versions the history of any care need could be read by changing the Id. This
            block applies the Steps to Care access rules and hides the other (secondary) blocks on the page. It runs in
            OnLoad, on every request, because RockPage.HideSecondaryBlocks only reaches blocks already in the control tree.

            Reason: Protect the Care Need History page on Rock versions before 17.11.
        */

        /// <summary>
        /// Raises the <see cref="E:System.Web.UI.Control.Load" /> event.
        /// </summary>
        /// <param name="e">The <see cref="T:System.EventArgs" /> object that contains the event data.</param>
        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            var careNeedId = PageParameter( PageParameterKey.CareNeedId ).AsInteger();
            if ( careNeedId <= 0 )
            {
                return;
            }

            var careNeed = new CareNeedService( new RockContext() ).Get( careNeedId );
            if ( careNeed != null && !CareUtilities.CanViewCareNeed( careNeed, CurrentPerson ) )
            {
                nbAccessDenied.Visible = true;
                RockPage.HideSecondaryBlocks( this, true );
            }
        }

        #endregion Base Control Methods
    }
}

///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// PredefinedEquipmentPickupEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IPredefinedEquipmentPickupEntityData :
		IPlayerAbilitySpatialPickupEntityData
	{
		/// <remarks>
		/// VisualUnlocks: 'PredefinedVisualUnlocks' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { VisualUnlocks: null } in Glacier.<br/>
		/// </remarks>
		IPredefinedVisualUnlocks VisualUnlocks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attachments: 'PredefinedAttachments' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Attachments: null } in Glacier.<br/>
		/// </remarks>
		IPredefinedAttachments Attachments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

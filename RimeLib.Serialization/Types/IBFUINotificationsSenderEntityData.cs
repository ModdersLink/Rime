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
	/// BFUINotificationsSenderEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IBFUINotificationsSenderEntityData :
		IEntityData
	{
		/// <remarks>
		/// NotificationDataBindingDefinition: 'DiceDataBindingDefinitionReference' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TypeRef: { TypeInfo: null, Asset: null }, Asset: null } in Glacier.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionReference NotificationDataBindingDefinition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Metadata: 'notificationMetaData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { NotificationName: "UNSET" } in Glacier.<br/>
		/// </remarks>
		InotificationMetaData Metadata
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NotificationCategory: 'UINotificationCategory' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		UINotificationCategory NotificationCategory
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToLive: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4.0 in Glacier.<br/>
		/// </remarks>
		float TimeToLive
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Priority: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint Priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimationTime: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4.0 in Glacier.<br/>
		/// </remarks>
		float AnimationTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseCategoryTimings: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool UseCategoryTimings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsQueueable: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool IsQueueable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

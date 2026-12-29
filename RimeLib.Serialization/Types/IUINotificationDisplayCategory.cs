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
	/// UINotificationDisplayCategory, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IUINotificationDisplayCategory :
		IDataContainer
	{
		/// <remarks>
		/// NotificationTypeInfoRef: 'TypeInfoRef' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Beyond, { TypeInfo: null, Asset: null } in Morrison.<br/>
		/// </remarks>
		ITypeInfoRef NotificationTypeInfoRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSuspended: 'BoolProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBoolProvider? IsSuspended
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSuppressed: 'BoolProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IBoolProvider? IsSuppressed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ID: 'UINotificationCategoryID' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: 310691100 in Beyond, Morrison.<br/>
		/// </remarks>
		UINotificationCategoryID ID
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

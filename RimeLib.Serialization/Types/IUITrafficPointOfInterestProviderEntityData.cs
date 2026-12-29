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
	/// UITrafficPointOfInterestProviderEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// Default of UIPointOfInterestProviderEntityData.RotateIcon: true in Jupiter.<br/>
	/// </remarks>
	public interface IUITrafficPointOfInterestProviderEntityData :
		IUIPointOfInterestProviderEntityData
	{
		/// <remarks>
		/// TrafficIconTextureId: 'CString' in Jupiter.<br/>
		/// Flags: LayoutImmutable in Jupiter.<br/>
		/// Default: "icon_traffic" in Jupiter.<br/>
		/// </remarks>
		string TrafficIconTextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

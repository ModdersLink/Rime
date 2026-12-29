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
	/// NosComponentProxyData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// Default of ProxyData.SourceType: "RaceVehicleEffectsShared.NOSComponentData" in Excalibur, Roboto, "RaceCommon.NOSComponentData" in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface INosComponentProxyData :
		IComponentProxyData
	{
		/// <remarks>
		/// Realm: 'Realm' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 2 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

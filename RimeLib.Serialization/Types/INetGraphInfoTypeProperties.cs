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
	/// NetGraphInfoTypeProperties, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca.<br/>
	/// </remarks>
	public interface INetGraphInfoTypeProperties
	{
		/// <remarks>
		/// InfoTypeData: 'NetGraphInfoTypeData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Color: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Title: "", Unit: "", MaxValue: 1.0, ClampMax: 0.0, ClampMin: 0.0, DrawInGraph: true, DrawInStats: true } in Casablanca.<br/>
		/// </remarks>
		INetGraphInfoTypeData InfoTypeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfoType: 'NetworkPerfOverlayInfoType' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		NetworkPerfOverlayInfoType InfoType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

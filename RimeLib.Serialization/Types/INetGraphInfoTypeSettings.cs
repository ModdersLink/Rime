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
	/// NetGraphInfoTypeSettings, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface INetGraphInfoTypeSettings :
		IAsset
	{
		/// <remarks>
		/// InfoTypeProperties: 'NetGraphInfoTypeProperties[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<INetGraphInfoTypeProperties> InfoTypeProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultValues: 'NetGraphInfoTypeData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { Color: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, Title: "", Unit: "", MaxValue: 1.0, ClampMax: 0.0, ClampMin: 0.0, DrawInGraph: true, DrawInStats: true } in Casablanca.<br/>
		/// </remarks>
		INetGraphInfoTypeData DefaultValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalValueColor: 'UIElementColor' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Casablanca.<br/>
		/// </remarks>
		IUIElementColor CriticalValueColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

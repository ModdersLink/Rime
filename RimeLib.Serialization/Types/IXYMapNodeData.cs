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
	/// XYMapNodeData, declared in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IXYMapNodeData :
		IAudioGraphNodeData
	{
		/// <summary>
		/// The type of XYMapNodeData.Regions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IXYMapGroup?&gt;: 'XYMapGroup[]' from Genesis, Jupiter.<br/>
		/// IList&lt;IXYMapEntry?&gt;: 'XYMapEntry[]' from Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		public union RegionsUnion(IList<IXYMapGroup?>, IList<IXYMapEntry?>);

		/// <remarks>
		/// In: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Default: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Default
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Out: 'AudioGraphNodePort' in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Genesis, Havana, Jupiter, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Out
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Regions: 'XYMapGroup[]' in Genesis, Jupiter, 'XYMapEntry[]' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Genesis, Havana, Jupiter, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		RegionsUnion Regions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

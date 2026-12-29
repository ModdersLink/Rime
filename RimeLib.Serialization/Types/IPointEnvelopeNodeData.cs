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
	/// PointEnvelopeNodeData, declared in Havana, NFS12, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, NFS12, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IPointEnvelopeNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// X: 'AudioGraphNodePort' in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Havana, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort X
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Y: 'AudioGraphNodePort' in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Havana, PVZGW2, none in NFS12, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Y
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Region: 'AudioGraphNodePort' in Havana, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable in Havana, PVZGW2, Blittable | Homogeneous in PVZGW3.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Havana, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IAudioGraphNodePort Region
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Envelope: 'MultiPointLine' in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Flags: none in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// Default: { Points: null } in Havana, NFS12, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		IMultiPointLine Envelope
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

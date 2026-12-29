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
	/// PoseFrequency, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IPoseFrequency :
		IDataContainer
	{
		/// <remarks>
		/// Pose: 'PoseDefinition' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IPoseDefinition? Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Frequency: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float Frequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

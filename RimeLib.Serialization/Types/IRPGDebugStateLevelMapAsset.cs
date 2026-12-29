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
	/// RPGDebugStateLevelMapAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IRPGDebugStateLevelMapAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// ProgressionBuckets: 'RPGDebugProgressionBucketData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IRPGDebugProgressionBucketData> ProgressionBuckets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DebugRPGLevelMap: 'RPGDebugArchetypeStateMapping[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IRPGDebugArchetypeStateMapping> DebugRPGLevelMap
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// MeshDefinitionSignificanceBoneMask, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IMeshDefinitionSignificanceBoneMask :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// SignificanceExcludedBones: 'SignificanceExcludedBones[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISignificanceExcludedBones?> SignificanceExcludedBones
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnusedBoneIndices: 'UInt16[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ushort> UnusedBoneIndices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

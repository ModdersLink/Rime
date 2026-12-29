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
	/// PlanarGrassMaterialLink, declared in FC25, FC26, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPlanarGrassMaterialLink :
		IDataContainer
	{
		/// <remarks>
		/// PitchMaterialTag: 'MeshMaterialTagAsset' in Madden26.<br/>
		/// Flags: none in Madden26.<br/>
		/// </remarks>
		IMeshMaterialTagAsset? PitchMaterialTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

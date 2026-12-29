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
	/// MeshWrapBindComponentData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IMeshWrapBindComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// WrapAsset: 'MeshWrapDataAsset' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IMeshWrapDataAsset? WrapAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseMeshAsset: 'MeshWrapBaseDataAsset' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: none in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IMeshWrapBaseDataAsset? BaseMeshAsset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

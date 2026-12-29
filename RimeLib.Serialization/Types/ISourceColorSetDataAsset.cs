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
	/// SourceColorSetDataAsset, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISourceColorSetDataAsset :
		IAsset
	{
		/// <remarks>
		/// Meshes: 'SourceColorSetMesh[]' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISourceColorSetMesh> Meshes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

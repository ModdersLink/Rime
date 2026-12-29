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
	/// SourceColorSetMesh, declared in Dingo, Dingo_1.0.32.5, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
	/// </remarks>
	public interface ISourceColorSetMesh
	{
		/// <remarks>
		/// MeshName: 'CString' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden26, LayoutImmutable in Madden25.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		string MeshName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorSets: 'SourceColorSet[]' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISourceColorSet> ColorSets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Faces: 'SourceColorSetFaceDescription[]' in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, Madden25, Madden26.<br/>
		/// </remarks>
		IList<ISourceColorSetFaceDescription> Faces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// MeshCollisionClusteringData, declared in FC25, FC26, Glacier, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden26.<br/>
	/// </remarks>
	public interface IMeshCollisionClusteringData
	{
		/// <remarks>
		/// BaseCapsuleMasks: 'UInt32[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> BaseCapsuleMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvFilterCapsuleMasks: 'UInt32[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> UvFilterCapsuleMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UvFilterSphereMasks: 'UInt32[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> UvFilterSphereMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OptionalUvFilter: 'TextureBaseAsset[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<ITextureBaseAsset?> OptionalUvFilter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColliderMeshName: 'CString' in FC25, FC26, Glacier, Madden26.<br/>
		/// Flags: LayoutImmutable in FC25, none in FC26, Glacier, Madden26.<br/>
		/// Default: "" in FC25, FC26, Glacier, Madden26.<br/>
		/// </remarks>
		string ColliderMeshName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseSphereMasks: 'UInt32[]' in FC25, Glacier, Madden26.<br/>
		/// Flags: none in FC25, Glacier, Madden26.<br/>
		/// </remarks>
		IList<uint> BaseSphereMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseGenCapsuleMasks: 'UInt32[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<uint> BaseGenCapsuleMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

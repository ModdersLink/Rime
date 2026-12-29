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
	/// dingoMorphLiteAsset, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IdingoMorphLiteAsset :
		IAsset
	{
		/// <summary>
		/// The type of dingoMorphLiteAsset.Mesh, which differs between games.
		/// </summary>
		/// <remarks>
		/// IobjectBlueprint?: 'objectBlueprint' from Dingo.<br/>
		/// IObjectBlueprint?: 'ObjectBlueprint' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union MeshUnion(IobjectBlueprint?, IObjectBlueprint?);

		/// <remarks>
		/// _field_0x64f12ab7: '_type_0xaed77115' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		I_type_0xaed77115? _field_0x64f12ab7
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mesh: 'objectBlueprint' in Dingo, 'ObjectBlueprint' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		MeshUnion Mesh
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x6f7a361f: '_type_0x1e89a184' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		I_type_0x1e89a184? _field_0x6f7a361f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

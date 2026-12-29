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
	/// MaterialSwapData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IMaterialSwapData
	{
		/// <remarks>
		/// ReplacementMaterial: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl ReplacementMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetMaterial: 'MaterialDecl' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Packed: 0 } in Glacier.<br/>
		/// </remarks>
		IMaterialDecl TargetMaterial
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

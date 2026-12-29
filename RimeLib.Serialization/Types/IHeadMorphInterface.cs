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
	/// HeadMorphInterface, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IHeadMorphInterface :
		IDataContainer
	{
		/// <remarks>
		/// TargetsId: 'Guid' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Contact.<br/>
		/// </remarks>
		Guid TargetsId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Presets: 'HeadMorphPresetInterface[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeadMorphPresetInterface> Presets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Blends: 'HeadMorphBlendInterface[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IHeadMorphBlendInterface> Blends
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

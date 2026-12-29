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
	/// BWProgrammableBlendMaskAsset, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWProgrammableBlendMaskAsset :
		IBlendMaskControllerAsset
	{
		/// <remarks>
		/// CSMAnimationControlStruct: 'PointerAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPointerAsset? CSMAnimationControlStruct
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultBlendMaskController: 'BlendMaskControllerAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBlendMaskControllerAsset? DefaultBlendMaskController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

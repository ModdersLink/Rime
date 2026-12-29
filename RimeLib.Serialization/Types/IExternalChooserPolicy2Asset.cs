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
	/// ExternalChooserPolicy2Asset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IExternalChooserPolicy2Asset :
		IChooserPolicyAsset
	{
		/// <remarks>
		/// PointerValueRef: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? PointerValueRef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

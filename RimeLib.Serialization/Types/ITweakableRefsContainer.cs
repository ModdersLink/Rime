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
	/// TweakableRefsContainer, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Kingston.<br/>
	/// </remarks>
	public interface ITweakableRefsContainer :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// TweakableRefs: 'TweakableRef[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<ITweakableRef> TweakableRefs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

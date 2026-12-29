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
	/// AmbassadorAnimationDistillAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAmbassadorAnimationDistillAsset :
		IAntAsset
	{
		/// <remarks>
		/// AmbassadorAnimationsDB: 'ContextDatabaseAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IContextDatabaseAsset? AmbassadorAnimationsDB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AmbassadorAnimationStateInfo: 'PointerAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IPointerAsset? AmbassadorAnimationStateInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

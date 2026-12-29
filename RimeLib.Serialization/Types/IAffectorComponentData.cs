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
	/// AffectorComponentData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IAffectorComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// DefaultAffectors: 'ApplyAffectorCollection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IApplyAffectorCollection? DefaultAffectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

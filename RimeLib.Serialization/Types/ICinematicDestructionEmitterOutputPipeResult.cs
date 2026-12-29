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
	/// CinematicDestructionEmitterOutputPipeResult, declared in Contact, Incom, Pamplona, Tunguska, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
	/// </remarks>
	public interface ICinematicDestructionEmitterOutputPipeResult :
		ICinematicDestructionOutputPipeResult
	{
		/// <remarks>
		/// Attributes: 'CinematicDestructionEmitterOutputPipeAttribute[]' in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// Flags: none in Contact, Incom, Pamplona, Tunguska, Walrus.<br/>
		/// </remarks>
		IList<ICinematicDestructionEmitterOutputPipeAttribute> Attributes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

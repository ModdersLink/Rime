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
	/// DA3FadeRiftEntityData, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// </remarks>
	public interface IDA3FadeRiftEntityData :
		IEntityData
	{
		/// <remarks>
		/// Phases: 'DA3FadeRiftPhase[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IDA3FadeRiftPhase> Phases
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

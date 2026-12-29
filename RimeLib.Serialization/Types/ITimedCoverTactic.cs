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
	/// TimedCoverTactic, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ITimedCoverTactic :
		ITimedTactic
	{
		/// <remarks>
		/// CoverQuery: 'CoverQueryData' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		ICoverQueryData? CoverQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CoverSettings: 'AICoverControlSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IAICoverControlSettings? CoverSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

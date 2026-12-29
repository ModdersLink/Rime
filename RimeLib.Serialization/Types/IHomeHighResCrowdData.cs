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
	/// HomeHighResCrowdData, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface IHomeHighResCrowdData :
		IDataContainer
	{
		/// <remarks>
		/// HighResCrowdFansHome: 'HighResCrowdFanDesc[]' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IList<IHighResCrowdFanDesc> HighResCrowdFansHome
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

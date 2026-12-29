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
	/// AiBodyScaleDataCollection, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IAiBodyScaleDataCollection :
		IDataContainer
	{
		/// <remarks>
		/// AiScales: 'AiBodyScaleData[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IAiBodyScaleData> AiScales
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

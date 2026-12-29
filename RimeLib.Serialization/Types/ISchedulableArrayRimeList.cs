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
	/// SchedulableArrayRimeList, declared in Incom, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, PVZGW3.<br/>
	/// </remarks>
	public interface ISchedulableArrayRimeList :
		IDataContainer
	{
		/// <remarks>
		/// ListItems: 'SchedulableArrayRimeElement[]' in Incom, PVZGW3.<br/>
		/// Flags: none in Incom, PVZGW3.<br/>
		/// </remarks>
		IList<ISchedulableArrayRimeElement?> ListItems
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

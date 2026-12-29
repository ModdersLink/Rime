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
	/// PersonnelContainer, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IPersonnelContainer :
		IDataContainer
	{
		/// <remarks>
		/// Tags: 'PersonnelTag[]' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		IList<IPersonnelTag?> Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// OpticksGamePresetList, declared in FC25, FC26, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden26.<br/>
	/// </remarks>
	public interface IOpticksGamePresetList :
		IDataContainer
	{
		/// <summary>
		/// The type of OpticksGamePresetList.Array, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IOpticksPresetData?&gt;: 'OpticksPresetData[]' from FC25.<br/>
		/// IList&lt;IOpticksGamePresetData?&gt;: 'OpticksGamePresetData[]' from FC26, Madden26.<br/>
		/// </remarks>
		public union ArrayUnion(IList<IOpticksPresetData?>, IList<IOpticksGamePresetData?>);

		/// <remarks>
		/// Array: 'OpticksPresetData[]' in FC25, 'OpticksGamePresetData[]' in FC26, Madden26.<br/>
		/// Flags: none in FC25, FC26, Madden26.<br/>
		/// </remarks>
		ArrayUnion Array
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

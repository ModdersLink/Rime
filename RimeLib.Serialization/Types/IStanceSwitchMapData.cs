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
	/// StanceSwitchMapData, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IStanceSwitchMapData
	{
		/// <summary>
		/// The type of StanceSwitchMapData.Inputs, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Casablanca, Tunguska.<br/>
		/// IList&lt;EntryInputAction&gt;: 'EntryInputAction[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union InputsUnion(IList<int>, IList<EntryInputAction>);

		/// <remarks>
		/// Inputs: 'Int32[]' in Casablanca, Tunguska, 'EntryInputAction[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		InputsUnion Inputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Stance: 'Int32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		int Stance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// QuestParameter, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Roboto.<br/>
	/// </remarks>
	public interface IQuestParameter
	{
		/// <remarks>
		/// Ranges: 'QuestParameterRange[]' in Roboto.<br/>
		/// Flags: none in Roboto.<br/>
		/// </remarks>
		IList<IQuestParameterRange> Ranges
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Increment: 'Int32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		int Increment
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

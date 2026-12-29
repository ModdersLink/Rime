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
	/// EcsArrayEdit, declared in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEcsArrayEdit
	{
		/// <summary>
		/// The type of EcsArrayEdit.Append, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IEcsValuePair&gt;: 'EcsValuePair[]' from Dingo, Dingo_1.0.32.5, FC26.<br/>
		/// IList&lt;BoxedValueRef&gt;: 'BoxedValueRef[]' from FC25, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		public union AppendUnion(IList<IEcsValuePair>, IList<BoxedValueRef>);

		/// <remarks>
		/// Elements: 'EcsValuePair[]' in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IList<IEcsValuePair> Elements
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Append: 'EcsValuePair[]' in Dingo, Dingo_1.0.32.5, FC26, 'BoxedValueRef[]' in FC25, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5, FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		AppendUnion Append
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

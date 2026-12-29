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
	/// EnumBlendMapping, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IEnumBlendMapping
	{
		/// <summary>
		/// The type of EnumBlendMapping.Items, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;IHeadItemToNodeMap&gt;: 'HeadItemToNodeMap[]' from Madden25.<br/>
		/// IList&lt;ICharacterItemToBlendNodeMap&gt;: 'CharacterItemToBlendNodeMap[]' from Madden26.<br/>
		/// </remarks>
		public union ItemsUnion(IList<IHeadItemToNodeMap>, IList<ICharacterItemToBlendNodeMap>);

		/// <remarks>
		/// BaseMappingData: 'BlendMappingData' in Madden25, Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// Default: { NodeName: "", LoadoutSlot: 0 } in Madden25, Madden26.<br/>
		/// </remarks>
		IBlendMappingData BaseMappingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'HeadItemToNodeMap[]' in Madden25, 'CharacterItemToBlendNodeMap[]' in Madden26.<br/>
		/// Flags: none in Madden25, Madden26.<br/>
		/// </remarks>
		ItemsUnion Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisabledValue: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 0.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float DisabledValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnabledValue: 'Float32' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 1.0 in Madden25, Madden26.<br/>
		/// </remarks>
		float EnabledValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// DingoRenderbonesData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoRenderbonesData :
		IRenderbonesData
	{
		/// <summary>
		/// The type of DingoRenderbonesData.BlendColliders, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x694fa534&gt;: '_type_0x694fa534[]' from Dingo.<br/>
		/// IList&lt;I_type_0x902a1f94&gt;: '_type_0x902a1f94[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union BlendCollidersUnion(IList<I_type_0x694fa534>, IList<I_type_0x902a1f94>);

		/// <remarks>
		/// _field_0x37a15a9b: '_type_0x4a99cab9[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x4a99cab9> _field_0x37a15a9b
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlendColliders: '_type_0x694fa534[]' in Dingo, '_type_0x902a1f94[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		BlendCollidersUnion BlendColliders
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x9d215866: '_type_0x2bd470ef[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<I_type_0x2bd470ef> _field_0x9d215866
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xc4c3d68c: 'Boolean[]' in Dingo.<br/>
		/// Flags: none in Dingo.<br/>
		/// </remarks>
		IList<bool> _field_0xc4c3d68c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7ea0093e: '_type_0xbd1d9a79[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0xbd1d9a79> _field_0x7ea0093e
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x0400d704: '_type_0x1df91f4e[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<I_type_0x1df91f4e> _field_0x0400d704
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x2516c2e2: 'Boolean[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<bool> _field_0x2516c2e2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
